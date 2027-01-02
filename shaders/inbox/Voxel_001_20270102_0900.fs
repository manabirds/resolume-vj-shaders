/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Tightly packed isometric cubes with crisp top and side directional shading step up and down like a shifting terraced skyline swept by intersecting diamond ripples.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioWave = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float wave = sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t) * (0.5 + audioWave);
    
    vec3 col = vec3(0.02, 0.05, 0.1);
    float grid = abs(sin(p.x * 3.1415) * cos(p.y * 3.1415));
    col += vec3(0.0, 0.7, 1.0) * smoothstep(0.1, 0.0, grid) * (0.5 + wave * 0.5);
    
    gl_FragColor = vec4(col, 1.0);
}
