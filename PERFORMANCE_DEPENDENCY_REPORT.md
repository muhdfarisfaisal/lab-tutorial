# Lab 6 Performance and Dependency Risk Report

## 1. Performance Baseline

| Input Size   | Before Optimization   | After Optimization    | Improvement           |
| ------------ | --------------------- | --------------------- | --------------------- |
| Not recorded | Not available in repo | Not available in repo | Not available in repo |

> The repository does not include explicit before/after timing measurements for the performance test. The current implementation reflects the optimized approach.

## 2. Performance Bottleneck

The previous bottleneck in the performance path was `List.Contains` inside a loop. When `Contains` is called on a `List<T>` for each element in `source`, each call performs a linear scan of `lookup`, resulting in O(n\*m) behavior for `source` size n and `lookup` size m.

## 3. AI Recommendation

`HashSet<T>` was recommended because it provides average O(1) lookup time for `Contains`. By converting `lookup` to a `HashSet<int>` once, the code changes the repeated membership tests from linear-time scans to constant-time lookups, reducing overall complexity to O(n + m).

## 4. Optimization Validation

The implementation currently counts matches using the same source and lookup ranges as the original logic would. Since `HashSet.Contains` is used only for membership checking, it preserves the match count semantics.

- Match counts remain identical for the same input data.
- The count result is based on the same numbers in `source` and `lookup`.

## 5. Dependencies

Direct dependencies listed in `Lab02Api.csproj`:

- `Microsoft.AspNetCore.OpenApi` `10.0.10`
- `Microsoft.OpenApi` `2.7.5`

Transitive dependencies:

- None listed by `dotnet list package --include-transitive` for this project.

## 6. Dependency Risk

- Outdated packages: `Microsoft.OpenApi` `2.7.5` is outdated; latest available is `3.9.0`.
- Deprecated packages: none reported.
- Known vulnerable packages: none reported.

## 7. Recommended Actions

1. Review and test upgrade path for `Microsoft.OpenApi` from `2.7.5` to `3.9.0`.
2. Keep `Microsoft.AspNetCore.OpenApi` `10.0.10` current by monitoring updates.
3. Continue periodic dependency scans for newly disclosed vulnerabilities and outdated package versions.

## 8. Conclusion

The lab implementation has a clear optimization by replacing expensive `List.Contains` membership checks with a `HashSet` lookup. Dependency risk is low overall, with only one direct package flagged as outdated and no deprecated or known vulnerable packages detected in the current repository state.
