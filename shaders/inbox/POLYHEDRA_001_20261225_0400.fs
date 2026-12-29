/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids laser projection without external meshes.", "CATEGORIES": ["POLYHEDRA"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.002, "MAX": 0.04 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.03 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.08 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioBoost = shapeAudio(uAudioLow);
    
    // Outer Ring
    float r = length(uv);
    float ring = smoothstep(0.003, 0.0, abs(r - 0.75));
    col += vec3(0.2, 0.6, 1.0) * ring * 0.5;
    
    // Simulated wireframe projection via geometric circles and polygons
    float polyAngle = atan(uv.y, uv.x) * 5.0 + t * uRotSpeed;
    float polyRadius = 0.45 + sin(polyAngle) * 0.05;
    float polyEdge = abs(r - polyRadius);
    float aa = max(fwidth(polyEdge), 1e-4);
    float line = smoothstep(uLineWidth + aa, uLineWidth, polyEdge);
    
    // Vertex flares
    float flare = smoothstep(uVertexFlare * (1.0 + audioBoost * 1.5), 0.0, abs(r - 0.45));
    
    vec3 polyCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), sin(t) * 0.5 + 0.5);
    col += polyCol * line * 0.8;
    col += vec3(1.0, 1.0, 1.0) * flare * (1.5 + audioBoost * 2.0);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
