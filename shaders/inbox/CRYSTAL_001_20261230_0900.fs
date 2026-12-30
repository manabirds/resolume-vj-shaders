/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A journey through an endless corridor of hyper-reflective cut crystal, where grazing spotlights trigger dazzling four-point diamond starbursts along every razor-sharp bevel.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 p = uv * uScale;
    p = mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2)) * p;
    float pattern = sin(p.x * 3.0 + t) * cos(p.y * 3.0 - t);
    vec3 col = vec3(0.1, 0.4, 0.8) * abs(pattern) + vec3(0.8, 0.9, 1.0) * pow(abs(sin(p.x * p.y + t)), 8.0) * uSparkle;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
