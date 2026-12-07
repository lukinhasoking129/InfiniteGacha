import bpy,json
o=bpy.data.objects.new('DiagnosticOnly',None)
editor=bpy.context.scene.sequence_editor_create()
print(json.dumps({'objectDisplay':list(o.display.bl_rna.properties.keys()),'shading':list(bpy.context.scene.display.shading.bl_rna.properties.keys()),'stripMethods':[x.identifier for x in editor.strips.bl_rna.functions]}),flush=True)
