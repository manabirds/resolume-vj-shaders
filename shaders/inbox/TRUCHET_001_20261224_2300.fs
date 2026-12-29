/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Truchet tile dual-arc circuits LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.34));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
} 

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 st = uv * uScale + tCircle * 2.0;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float n = hash21(id);
    if(n < 0.5) gv.x *= -1.0;
    
    vec2 gv1 = gv - 0.5;
    vec2 gv2 = gv + 0.5;
    float d1 = abs(length(gv1) - 0.5);
    float d2 = abs(length(gv2) - 0.5);
    float d = min(d1, d2);
    
    float line = smoothstep(uLineWidth, 0.0, d);
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float pulse = sin(d * 20.0 - tCircle.x * 6.283) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 ice = vec3(0.7, 0.9, 1.0);
    
    col += cyan * line * (1.0 + pulse * 2.0) * (1.0 + audioP);
    col += ice * line * 0.5;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
