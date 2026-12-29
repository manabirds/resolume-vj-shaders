/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar circular waves intersect with a rotating parallel line grating to produce high-contrast moiré interference fringe patterns.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float r = length(uv);
    float ang = atan(uv.y, uv.x) + t;
    float wave1 = sin(r * uDensity - t * 4.0);
    float wave2 = sin((uv.x * cos(t) - uv.y * sin(t)) * uDensity * 0.8);
    float moire = abs(wave1 * wave2);
    float colVal = exp(-moire * uSharpness);
    vec3 col = vec3(0.0, 0.85, 1.0) * colVal + vec3(0.9, 0.2, 0.8) * (1.0 - colVal) * 0.3;
    col = acesApprox(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
