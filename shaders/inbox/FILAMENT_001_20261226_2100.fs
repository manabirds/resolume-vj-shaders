/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Jagged electrical discharge veins fracture erratically through central space, discharging intense secondary micro-arcs that illuminate microscopic dark corridors.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}
float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    vec2 shift = vec2(100.0);
    mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
    for (int i = 0; i < 3; ++i) {
        v += a * noise(p);
        p = rot * p * 2.0 + shift;
        a *= 0.5;
    }
    return v;
}
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0);
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 1.5;
    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    float symAngle = mod(angle, 6.2831853 / uSymmetry) - 3.14159265 / uSymmetry;
    vec2 p = vec2(cos(symAngle), sin(symAngle)) * radius * uScale;
    vec2 q = p + vec2(fbm(p + t), fbm(p - t));
    float f = fbm(q + t * 0.5);
    float arc = 1.0 - abs(f * 2.0 - 1.0);
    arc = pow(arc, uTightness) * (1.0 + audioBoost);
    vec3 col = vec3(0.05, 0.4, 1.0) * arc * 1.8;
    col += vec3(0.8, 0.9, 1.0) * pow(arc, 6.0) * 3.0;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.5, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
