/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uTunnelScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    vec3 col = vec3(0.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float z = fract(1.0 / (r + 0.05) - t * 0.5);
    float gate = abs(sin(theta * 4.0 + t * 2.0));
    float d = abs(uv.x * uv.y) * uTunnelScale;
    float grid = smoothstep(0.02, 0.05, abs(fract(d * 4.0 - t * 2.0) - 0.5));
    vec3 neonCyan = vec3(0.0, 1.0, 0.9);
    vec3 neonMagenta = vec3(1.0, 0.0, 0.6);
    float audio = shapeAudio(uAudioLow);
    col += mix(neonCyan, neonMagenta, gate) * (1.0 / (r + 0.1)) * (1.0 - grid) * 0.4;
    col += neonMagenta * pow(z, 4.0) * uGlow * (1.0 + audio * 2.0);
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
