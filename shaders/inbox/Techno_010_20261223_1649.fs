/*{ "ISFVSN": "2.0", "DESCRIPTION": "Industrial Monolith & Brutalist Techno Structure", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uSpecular", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopP = mod(TIME * speed * 0.2, 8.0) / 8.0;
    float t = loopP * 6.2831853;
    vec2 grid = abs(fract(uv * 4.0 + vec2(sin(t), cos(t))) - 0.5);
    float line = smoothstep(0.05, 0.0, min(grid.x, grid.y));
    float audioVal = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.15, 0.18, 0.2) * (1.0 - length(uv) * 0.5);
    col += vec3(1.0, 0.2, 0.1) * line * (1.0 + audioVal * 2.0) * uSpecular;
    gl_FragColor = vec4(col, 1.0);
}
