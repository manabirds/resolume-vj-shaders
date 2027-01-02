/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Anisotropic fractal noise curtains shimmer and fold into vertical luminous green and violet ribbons mimicking upper atmospheric plasma.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), f.x),
               mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}
float fbm(vec2 p) {
    float v = 0.0, a = 0.5;
    for(int i = 0; i < 4; i++) { v += a * noise(p); p *= 2.0; a *= 0.5; }
    return v;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    vec2 st = vec2(uv.x * uScale, uv.y * 0.2 + t * 0.1);
    float n = fbm(st + fbm(st * 1.5 - t * 0.2));
    float curtain = smoothstep(uHeight, uHeight + 0.4, uv.y + n * 0.4);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float intensity = (1.0 - abs(uv.y)) * curtain * uIntensity * (1.0 + audioMod * 1.2);
    vec3 col = vec3(0.1, 0.9, 0.5) * intensity + vec3(0.5, 0.1, 0.8) * intensity * n;
    gl_FragColor = vec4(col, 1.0);
}
