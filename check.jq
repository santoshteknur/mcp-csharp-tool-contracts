def acceptable:
  ((has("isError")|not) or .isError==false) and
  (.content | type=="array" and any(.[]; type=="object" and .type=="text" and (.text|type=="string" and test("[^[:space:]]"))));
if type != "array" or length == 0 then error("Supply at least one case") else . end
| if (map(.id) | unique | length) != length then error("Duplicate case ID") else . end
| map(if (.id|type) != "string" or (.expected|type) != "boolean" or (.trace|type) != "object"
      then error("Malformed case") else . end
      | {id, expected, actual: (.trace | acceptable)})
| map(select(.expected != .actual))
| if length > 0 then error(tostring) else "All verdicts match" end
