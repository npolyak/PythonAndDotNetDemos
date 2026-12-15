def first_from_list_impl[T](lst: list[T]) -> T:
    if not lst:
        raise ValueError("List is empty")
    return lst[0]
