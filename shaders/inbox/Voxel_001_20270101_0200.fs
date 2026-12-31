/*{ "ISFVSN": "2.0", "DESCRIPTION": "An undulating architectural wave of rising and falling isometric cubes.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale * 4.0;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 id = floor(uv);
    vec2 f = fract(uv);
    float h = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) * (0.5 + kick);
    float cell = smoothstep(0.4, 0.45, abs(f.x - 0.5)) + smoothstep(0.4, 0.45, abs(f.y - 0.5));
    vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(0.8, 0.2, 1.0), h * 0.5 + 0.5) * (1.0 - cell * 0.7);
    col = acesApprox(col * uGlow);
    gl_FragColor = vec4(col, 1.0);
}
