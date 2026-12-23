/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "CATEGORIES": [ "VORTEX", "Plasma" ], "DESCRIPTION": "Logarithmic spiral plasma vortex main visual loop for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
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
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float logR = log(max(r, 0.001));
    float spiralCoord = logR * uSpiral - theta * uArms + t;
    vec2 st = vec2(spiralCoord, r * 3.0 - t * 0.5);
    float n = fbm(st);
    float ridge = pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
    float pattern = ridge * smoothstep(1.2, 0.1, r);
    pattern += audio * 0.4 * smoothstep(0.8, 0.0, r);
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * pattern * uGlow;
    col += vec3(0.1, 0.05, 0.3) * (1.0 - r * 0.8) * 1.5;
    col += vec3(0.6, 0.2, 0.9) * ridge * 0.5;
    col += vec3(1.0, 0.7, 0.2) * audio * ridge;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
