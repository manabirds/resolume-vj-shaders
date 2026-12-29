/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer4 / Main Visual] Full-frame symmetrical futuristic corridor of glowing neon arches.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    uv *= uScale;
    float audioKick = shapeAudio(uAudioLow);
    vec3 col = vec3(0.0);
    if (uv.y < 0.0) {
        uv.y = -uv.y + uReflectBlur * sin(uv.x * 10.0 + t);
    }
    vec2 p = uv / (uv.y + 1.5);
    float z = mod(p.y * uArchSpacing - t * 2.0 + tCircle.x, 5.0);
    float arch = abs(abs(p.x) - 0.8) + abs(p.y - 0.5);
    float line = smoothstep(0.08, 0.02, arch);
    col = vec3(0.0, 0.8, 1.0) * line * uGlow * (1.0 + audioKick * 1.5) / (z * uFogDensity + 0.5);
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
