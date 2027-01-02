/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glowing Truchet tile dual-arc circuits form an interlocking labyrinth of pathways where luminous energy pulses navigate randomized geometric turns. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 st = uv * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float h = hash21(id);
    if (h > 0.5) gv.x *= -1.0;
    
    vec2 gv1 = gv - 0.5;
    vec2 gv2 = gv + 0.5;
    float d1 = abs(length(gv1) - 0.5);
    float d2 = abs(length(gv2) - 0.5);
    float d = min(d1, d2);
    
    float wire = smoothstep(uLineWidth, 0.0, d);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float pulse = sin(d * 20.0 - t * 6.0 + h * 6.28);
    float glow = wire * (0.5 + 0.5 * pulse) * (1.0 + 2.0 * audioMod);
    
    vec3 col = vec3(0.0, 0.7, 1.0) * glow;
    if (h > 0.7) col = vec3(0.9, 0.3, 1.0) * glow;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
