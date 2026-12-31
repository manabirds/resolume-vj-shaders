/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking dual-arc geometric tiles form an endless maze of glowing digital circuits through which bright data pulses race.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    vec2 id = floor(p);
    vec2 gv = fract(p) - 0.5;
    
    float n = hash21(id);
    if (n < 0.5) gv.x = -gv.x;
    
    vec2 circCenter = gv.x > gv.y ? vec2(-0.5, 0.5) : vec2(0.5, 0.5);
    float d = abs(length(gv - circCenter) - 0.5);
    
    float audioBoost = shapeAudio(uAudioLow);
    float line = smoothstep(uLineWidth, uLineWidth * 0.2, d);
    
    float angle = atan(gv.y - circCenter.y, gv.x - circCenter.x);
    float pulse = sin(angle * 4.0 - t * 3.0 + n * 6.283);
    
    vec3 col = vec3(0.1, 0.9, 0.8) * line * (0.5 + 0.5 * pulse + audioBoost * 1.5);
    col += vec3(0.8, 0.2, 0.9) * smoothstep(uLineWidth * 0.4, 0.0, d);
    
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
