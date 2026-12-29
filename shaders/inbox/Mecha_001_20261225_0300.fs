/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sci-fi mecha reactor core with interlocking gears and metallic 3D rim lighting.", "CATEGORIES": [ "Mecha", "Overlay", "LED" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    
    // Plasma core
    float core = smoothstep(0.3 + aLow * 0.2, 0.0, r);
    col += vec3(0.0, 0.7, 1.0) * core * uGlow;
    
    // Rotating turbine / gears
    float teeth = sin(theta * 16.0 + t * 4.0);
    float gearRing = smoothstep(0.03, 0.0, abs(r - 0.35) - max(0.0, teeth * 0.05));
    col += vec3(0.8, 0.9, 1.0) * gearRing;
    
    // Outer HUD ring
    float hud = smoothstep(0.01, 0.0, abs(r - 0.55)) * (sin(theta * 8.0 - t * 2.0) * 0.5 + 0.5);
    col += vec3(1.0, 0.3, 0.8) * hud;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
