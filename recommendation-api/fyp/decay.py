"""
Time decay of a user's interest in a topic.

ActualityScore and ShortTermWeight fade with the time since the user's last
interaction in that topic: value * exp(-days / DECAY_DAYS) (description.txt:
"ActualityScore = exp(-days_since_last_interaction / 7)"). The decay is applied
when a profile is read, so no background job is needed: a user who has not been
around for weeks gets a feed driven by long-term interests, and the next
interaction starts from the faded values.
"""

DECAY_DAYS = 7.0

_FACTOR = (
    'EXP(-EXTRACT(EPOCH FROM (NOW() - COALESCE("LastInteractionAt", NOW()))) '
    f"/ {DECAY_DAYS * 86400:.1f})"
)

# Select list for profile weights with the decay applied (column names unchanged).
PROFILE_WEIGHTS = (
    f'"ShortTermWeight" * {_FACTOR} AS "ShortTermWeight", '
    '"LongTermWeight", '
    f'"ActualityScore" * {_FACTOR} AS "ActualityScore"'
)
