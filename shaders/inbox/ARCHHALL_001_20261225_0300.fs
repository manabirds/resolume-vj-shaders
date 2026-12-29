/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer4 / Main Visual] Infinite Neon Arch Corridor with Wet Mirror Floor", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 p = uv * uScale;
    float z = fract(1.0 / (abs(p.y) + 0.1) - t * 0.5);
    vec3 col = vec3(0.0, 0.4, 0.9) * smoothstep(0.1, 0.0, abs(p.x) - z) * uGlow;
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
