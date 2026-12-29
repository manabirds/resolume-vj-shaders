/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours main visual loop.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), f.x),
               mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}
float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.5;
    float T = fbm(p) + uHeatBias + audio * 0.3;
    T = clamp(T, 0.0, 1.0);
    float contour = abs(sin(T * 20.0)) * uContourBoost;
    vec3 col = vec3(0.0);
    vec3 cobalt = vec3(0.0, 0.1, 0.5);
    vec3 magenta = vec3(0.8, 0.1, 0.6);
    vec3 yellow = vec3(1.0, 0.9, 0.1);
    col = mix(cobalt, magenta, smoothstep(0.0, 0.5, T));
    col = mix(col, yellow, smoothstep(0.5, 1.0, T));
    col += vec3(contour);
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
