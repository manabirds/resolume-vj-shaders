/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 st = uv * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float n = hash21(id);
    if(n < 0.5) gv.x *= -1.0;
    
    vec2 dc = gv - 0.5;
    float d1 = abs(length(dc) - 0.5);
    vec2 cc = gv + 0.5;
    float d2 = abs(length(cc) - 0.5);
    
    float arc = min(d1, d2);
    float line = smoothstep(uLineWidth, 0.0, abs(arc));
    
    float angle = atan(gv.y, gv.x);
    float pulse = sin(angle * 4.0 - t * 4.0) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0);
    vec3 circuitCol = vec3(0.0, 0.9, 1.0) + vec3(sin(hueShift * 6.28), 0.0, cos(hueShift * 6.28));
    
    col += circuitCol * line * (1.0 + pulse * audioBoost * 2.0);
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
