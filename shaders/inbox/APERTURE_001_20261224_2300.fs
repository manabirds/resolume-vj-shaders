/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Geometric optical iris shutter with center safe zone for logos.", "CATEGORIES": ["APERTURE", "GEOMETRIC"], "CREDIT": "Expert VJ Shader Programmer", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed * 0.5, 6.2831853);
    float beat = shapeAudio(uAudioLow);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    // Interlocking blades
    float bladeAngle = 6.2831853 / max(uBlades, 3.0);
    float sector = mod(theta + t, bladeAngle) - bladeAngle * 0.5;
    float open = max(uOpenAmount + beat * 0.15, 0.35);
    
    float bladeEdge = abs(sector) - (open * 0.4 + 0.1 * sin(r * 2.0 - t));
    float d = abs(bladeEdge) / max(fwidth(bladeEdge), 0.0001);
    float line = smoothstep(0.25, 0.0, d);
    
    // Outer ticks
    float ticks = sin(theta * uTickDensity) * step(0.8, r) * step(r, 0.95);
    
    // Safe center zone mask
    float centerMask = smoothstep(0.25, 0.45, r);
    
    vec3 col = vec3(0.1, 0.7, 1.0) * line * uGlow;
    col += vec3(0.8, 0.9, 1.0) * max(0.0, ticks) * uGlow;
    col *= centerMask;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
