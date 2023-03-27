# Clear Request

Clear requests remove the content from individual slots, or from a whole panel.

When removing the content from a slot its history is cleared too,
and all associated resources are discarded.

## Single Slot

To clear a slot you need to specify the panel ID and the slot ID inside the panel.

```cs
await client.ClearSlot("my-panel", "my-slot");
```

## Whole Panel

To clear the content from all slots in a panel you just need to specify the panel ID.

```cs
await client.ClearPanel("my-panel");
```

----
Next: [**Evaluation Request**](eval-request.md)
