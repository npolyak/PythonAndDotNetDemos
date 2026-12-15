from typing import TypeVar
from dependent_py_code import first_from_list_impl

_T = TypeVar('T', int, float)

def hello_world(name: str) -> str:
    return f"Hello, {name}!"
 
def add_numbers(a: _T, b: _T) -> _T:
    return a + b

def first_from_list(lst: list[_T]) -> _T:
    if not lst:
        raise ValueError("List is empty")
    return lst[0]

def call_first_from_list(lst: list[_T]) -> _T:
    return first_from_list_impl(lst)


def first_from_int_list(lst: list[int]) -> int:
    return first_from_list_impl(lst)

#def add_numbers(a: int, b: int) -> int:
#    return a + b


class MyTestGenericsClass:
    def __init__(self, value: str) -> None:
        self.value = value
    def get_value(self) -> str:
        return self.value

def create_my_test_generics_class(value: str) -> MyTestGenericsClass:
    return MyTestGenericsClass(value)

def get_value_from_my_test_generics_class(test_generic_obj: MyTestGenericsClass) -> str:
    return test_generic_obj.value;
