/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Immersive anisotropic FBM northern lights aurora curtains.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float noise(vec2 p) {
    return sin(p.x * 10.0) * cos(p.y * 10.0) * 0.5 + 0.5;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = vec2(uv.x * uScale, uv.y * 0.2 + t);
    float n = 0.0;
    float amp = 0.5;
    for(int i = 0; i < 3; i++) {
        n += noise(p) * amp;
        p *= 2.0;
        amp *= 0.5;
    }
    float curtain = smoothstep(uHeight, uHeight + 0.4, uv.y + n * 0.3);
    curtain *= (1.0 - smoothstep(uHeight + 0.3, uHeight + 0.8, uv.y));
    vec3 col = vec3(0.05, 0.8, 0.5) * curtain;
    col += vec3(0.1, 0.2, 0.8) * curtain * 0.7;
    col *= uIntensity * (1.0 + shapeAudio(uAudioMid) * 0.8);
    gl_FragColor = vec4(col, 1.0);
}
