/*{ "ISFVSN": "2.0", "DESCRIPTION": "Heavy industrial brutalist structure and metal gate VJ loop", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapeAudio(uAudioLow);
    vec2 p = uv * uScale;
    vec2 grid = abs(fract(p + t * 0.2) - 0.5);
    float line = min(grid.x, grid.y);
    float gate = smoothstep(0.1, 0.05, line);
    vec3 col = vec3(0.2, 0.2, 0.25) + vec3(0.0, 0.8, 1.0) * gate * (1.0 + bass * 2.0);
    col *= uGlow;
    gl_FragColor = vec4(col, 1.0);
}
