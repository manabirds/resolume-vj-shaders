/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Truchet tile dual-arc circuits weave across the outer screen edges, leaving a pristine pitch-black negative space sanctuary in the center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 10.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec2 st = uv * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st);

    float h = hash21(id);
    if (h > 0.5) gv.x = 1.0 - gv.x;

    float d1 = abs(length(gv) - 0.5);
    float d2 = abs(length(gv - vec2(1.0, 1.0)) - 0.5);
    float d = min(d1, d2);

    float pulse = sin(d * 12.0 - t * 3.14159265 + audio * 3.0);
    float luma = smoothstep(uLineWidth, 0.0, d) * (0.5 + 0.5 * pulse);
    
    vec3 col = luma * vec3(0.0, 0.85, 1.0);
    col = col / (1.0 + col);
    luma = smoothstep(0.02, 0.08, dot(col, vec3(0.2126, 0.7152, 0.0722)));

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
