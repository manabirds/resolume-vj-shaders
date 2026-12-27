/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Full-frame deep-space gas clouds weave glowing ionized filaments through layered parallax stardust as slow cosmic shear currents reshape luminous ridges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash4(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float noise4(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash4(i), hash4(i + vec2(1.0, 0.0)), f.x),
               mix(hash4(i + vec2(0.0, 1.0)), hash4(i + vec2(1.0, 1.0)), f.x), f.y);
}
float fbm4(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
    for (int i = 0; i < 4; ++i) {
        v += a * noise4(p);
        p = rot * p * 2.0;
        a *= 0.5;
    }
    return v;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.2, 8.0);
    vec2 p = uv * uScale + vec2(cos(t * 0.5), sin(t * 0.3)) * 0.4;
    float n = fbm4(p);
    float ridged = pow(1.0 - abs(n * 2.0 - 1.0), 3.0) * uDensity;
    float stars = pow(hash4(uv * 40.0 + t), 20.0) * uStarfield;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.05, 0.02, 0.15) + vec3(0.1, 0.4, 0.8) * ridged + vec3(0.8, 0.3, 0.7) * pow(ridged, 2.0) + vec3(1.0) * stars;
    col *= (1.0 + audioMod * 0.5);
    gl_FragColor = vec4(col, 1.0);
}
