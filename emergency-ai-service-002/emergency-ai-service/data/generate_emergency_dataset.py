import csv
import random
from pathlib import Path


OUTPUT_FILE = Path("data/emergency_dataset.csv")
TARGET_COUNT = 12000


EVENT_TYPES = {
    "fire": {
        "subjects": [
            "горить квартира", "горить будинок", "палає гараж",
            "загорівся автомобіль", "видно дим з підвалу",
            "горить дах", "зайнялась електрощитова",
            "палає складське приміщення", "горить кіоск",
            "видно полум'я у квартирі"
        ],
        "verbs": [
            "повідомляють", "кажуть", "заявляють", "передають",
            "сусіди повідомили", "очевидці кажуть"
        ]
    },

    "traffic_accident": {
        "subjects": [
            "сталася ДТП", "зіткнулися дві машини", "автомобіль збив людину",
            "перекинувся автомобіль", "автобус зіткнувся з легковиком",
            "машина врізалась у стовп", "вантажівка перекрила дорогу",
            "мотоцикліст впав на дорозі", "аварія на перехресті",
            "автомобіль злетів у кювет"
        ],
        "verbs": [
            "повідомляють", "кажуть", "заявляють", "очевидці повідомили",
            "водії передають", "перехожі кажуть"
        ]
    },

    "gas_leak": {
        "subjects": [
            "чути запах газу", "можливий витік газу", "пошкоджена газова труба",
            "сильний запах газу в квартирі", "шипить газова труба",
            "люди скаржаться на запах газу", "після ремонту чути газ",
            "у під'їзді запах газу", "пошкоджено газовий стояк",
            "газ іде з плити"
        ],
        "verbs": [
            "мешканці повідомляють", "сусіди кажуть", "люди заявляють",
            "черговому передали", "очевидці повідомляють"
        ]
    },

    "flood": {
        "subjects": [
            "затопило підвал", "прорвало трубу", "вода заливає квартиру",
            "підтопило будинок", "вода тече у під'їзд",
            "підвал повністю у воді", "затопило дорогу",
            "після дощу підтопило двір", "каналізація вийшла назовні",
            "вода заливає магазин"
        ],
        "verbs": [
            "мешканці повідомляють", "сусіди кажуть", "люди заявляють",
            "черговому передали", "очевидці повідомляють"
        ]
    },

    "medical": {
        "subjects": [
            "людині стало погано", "людина втратила свідомість",
            "чоловік скаржиться на біль у серці", "жінка отримала травму",
            "людина не дихає", "дитині стало погано",
            "у чоловіка сильна кровотеча", "людина впала на вулиці",
            "потрібна термінова медична допомога", "людина отримала поранення"
        ],
        "verbs": [
            "повідомляють", "родичі кажуть", "перехожі повідомили",
            "сусіди заявляють", "люди просять допомоги"
        ]
    }
}


URGENCY_DETAILS = {
    "LOW": [
        "загрози життю немає",
        "ситуація контрольована",
        "постраждалих немає",
        "потрібна планова перевірка",
        "небезпека не поширюється",
        "люди перебувають у безпечному місці"
    ],

    "MEDIUM": [
        "потрібна перевірка оператором",
        "ситуація може погіршитись",
        "люди просять допомоги",
        "необхідно направити чергову службу",
        "обставини уточнюються",
        "є ризик ускладнення ситуації"
    ],

    "HIGH": [
        "є небезпека для людей",
        "ситуація швидко погіршується",
        "потрібна термінова допомога",
        "є ризик поширення небезпеки",
        "на місці багато людей",
        "потрібне швидке реагування"
    ],

    "CRITICAL": [
        "є постраждалі",
        "люди всередині",
        "є загроза життю",
        "людина не дихає",
        "є діти всередині",
        "сильне задимлення і люди заблоковані",
        "можливий вибух",
        "людина без свідомості",
        "багато постраждалих",
        "є загиблі"
    ]
}


ADDRESSES = [
    "на вулиці Головній 120",
    "на вулиці Руській 248",
    "на вулиці Героїв Майдану 15",
    "на проспекті Незалежності 90",
    "на вулиці Комарова 7",
    "на вулиці Хотинській 43",
    "на вулиці Сторожинецькій 21",
    "на вулиці Південно-Кільцевій 5",
    "на вулиці Шевченка 18",
    "на вулиці Франка 31",
    "на вулиці Кобилянської 12",
    "на вулиці Садовій 6",
    "на вулиці Зеленій 44",
    "на вулиці Центральній 3",
    "на вулиці Лісовій 27",
    "біля автовокзалу",
    "біля школи",
    "біля торгового центру",
    "біля лікарні",
    "у центрі міста"
]


NOISE_PHRASES = [
    "",
    "заявник дуже хвилюється",
    "зв'язок поганий",
    "оператор уточнює деталі",
    "люди кричать на фоні",
    "адресу повторили кілька разів",
    "інформація потребує уточнення",
    "дзвінок надійшов повторно",
    "заявник просить швидше приїхати",
    "на місці паніка"
]


def generate_text(event_type: str, urgency_level: str) -> str:
    event_data = EVENT_TYPES[event_type]

    verb = random.choice(event_data["verbs"])
    subject = random.choice(event_data["subjects"])
    address = random.choice(ADDRESSES)
    detail = random.choice(URGENCY_DETAILS[urgency_level])
    noise = random.choice(NOISE_PHRASES)

    templates = [
        "{verb}, що {address} {subject}, {detail}. {noise}",
        "{address} {subject}, {detail}. {noise}",
        "{verb}: {address} {subject}. {detail}. {noise}",
        "Термінове повідомлення: {address} {subject}, {detail}. {noise}",
        "Надійшов виклик: {address} {subject}. {detail}. {noise}",
        "Заявник повідомив, що {address} {subject}, {detail}. {noise}",
    ]

    template = random.choice(templates)

    text = template.format(
        verb=verb,
        address=address,
        subject=subject,
        detail=detail,
        noise=noise
    )

    return " ".join(text.split())


def generate_dataset(target_count: int):
    rows = []
    event_keys = list(EVENT_TYPES.keys())
    urgency_keys = list(URGENCY_DETAILS.keys())

    combinations = [
        (event_type, urgency_level)
        for event_type in event_keys
        for urgency_level in urgency_keys
    ]

    while len(rows) < target_count:
        event_type, urgency_level = random.choice(combinations)

        rows.append({
            "text": generate_text(event_type, urgency_level),
            "event_type": event_type,
            "urgency_level": urgency_level
        })

    random.shuffle(rows)
    return rows


def save_dataset(rows):
    OUTPUT_FILE.parent.mkdir(parents=True, exist_ok=True)

    with OUTPUT_FILE.open("w", encoding="utf-8", newline="") as file:
        writer = csv.DictWriter(
            file,
            fieldnames=["text", "event_type", "urgency_level"]
        )

        writer.writeheader()
        writer.writerows(rows)


if __name__ == "__main__":
    rows = generate_dataset(TARGET_COUNT)
    save_dataset(rows)

    print(f"Dataset saved to: {OUTPUT_FILE}")
    print(f"Total samples: {len(rows)}")