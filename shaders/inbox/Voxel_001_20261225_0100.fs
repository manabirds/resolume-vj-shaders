/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 3.0 }, { "NAME": "uGridSize", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uGridSize + vec2(t * 2.0, t);
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    float audio = shapeAudio(uAudioLow);
    float h = sin(ip.x * 0.5 + t) * cos(ip.y * 0.5 - t) * (1.0 + audio * 1.5);
    float d = max(abs(fp.x), abs(fp.y));
    float box = smoothstep(0.45, 0.4, d) - smoothstep(0.35, 0.3, d);
    vec3 col = vec3(0.0);
    vec3 cCyan = vec3(0.0, 0.8, 1.0);
    vec3 cMagenta = vec3(1.0, 0.0, 0.5);
    col += mix(cCyan, cMagenta, h * 0.5 + 0.5) * box * (h + 1.2) * uGlow;
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
