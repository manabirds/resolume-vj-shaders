/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Truchet tile dual-arc circuits.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 st = uv * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float n = hash21(id);
    if (n < 0.5) gv.x *= -1.0;
    
    vec2 circ1 = gv - vec2(0.5);
    vec2 circ2 = gv + vec2(0.5);
    float d1 = abs(length(circ1) - 0.5);
    float d2 = abs(length(circ2) - 0.5);
    float d = min(d1, d2);
    
    float arc = smoothstep(uLineWidth, uLineWidth - 0.02, d);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pulse = sin(d * 20.0 - t * 4.0) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * arc * (1.0 + pulse * audioBoost);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
