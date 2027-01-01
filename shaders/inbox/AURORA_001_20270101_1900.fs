/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Towering vertical curtains of emerald and violet northern lights ripple and fold across the upper skybox like glowing magnetic drapery shaken by solar wind.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
float noise(vec2 p) { return sin(p.x * 12.9898 + p.y * 78.233) * 43758.5453; }
float fbm(vec2 p) { float f = 0.0; f += 0.5 * sin(p.x + noise(p)); f += 0.25 * cos(p.y * 2.0 - p.x); return f; }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    for(int i = 1; i <= 4; i++) {
        float fi = float(i);
        vec2 p = vec2(uv.x * uScale + fi * 1.5, uv.y * 0.2 + t * 0.2 * fi);
        float n = fbm(p);
        float curtain = smoothstep(uHeight - 0.2, uHeight + 0.1, uv.y + n * 0.2);
        float falloff = exp(-abs(uv.y - uHeight + n * 0.1) * 6.0);
        vec3 layerCol = mix(vec3(0.05, 0.6, 0.4), vec3(0.4, 0.1, 0.6), fi / 4.0);
        col += layerCol * falloff * curtain * uIntensity * (1.0 + 2.5 * pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
    }
    gl_FragColor = vec4(col, 1.0);
}
