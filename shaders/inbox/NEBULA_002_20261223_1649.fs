/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Immersive deep-space nebula clouds, ionized gas filaments, and stardust for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define PI 3.14159265359
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float res = mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
                    mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
    return res;
}
float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 4; i++) {
        f += w * noise(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 p = uv * uScale;
    mat2 rot = mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2));
    p = rot * p;
    float n1 = fbm(p + vec2(cos(t * 0.5), sin(t * 0.3)) * 0.5);
    float n2 = fbm(p * 1.5 - vec2(sin(t * 0.4), cos(t * 0.2)) * 0.4);
    float filaments = pow(1.0 - abs(n1 - n2), 3.0) * uDensity;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.05, 0.02, 0.12) * (1.0 - length(uv) * 0.5);
    vec3 nebulaCol = mix(vec3(0.1, 0.4, 0.9), vec3(0.8, 0.2, 0.7), n1);
    nebulaCol = mix(nebulaCol, vec3(1.0, 0.7, 0.2), filaments * 0.5);
    col += nebulaCol * filaments * (1.2 + audioBoost * 2.0);
    float stars = step(0.97, hash(uv * 400.0 + vec2(t))) * uStarfield;
    col += vec3(stars * (0.8 + 0.5 * sin(t * 3.0 + uv.x * 10.0)));
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
