/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Periodic vertical glass flutes refract liquid light gradients into sharp chromatic dispersion bands across the full display frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioSh = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float ribCoord = fract(p.x * uRibs);
    float normalX = ribCoord - 0.5;
    float refOffset = normalX * (uRefraction + audioSh * 0.1);
    float flowY = p.y + sin(t + p.x * 3.0) * 0.1;
    float colPhase = flowY * uIridescence + t * 0.5 + refOffset * 4.0;
    vec3 col = vec3(
        0.5 + 0.5 * cos(colPhase + 0.0),
        0.5 + 0.5 * cos(colPhase + 2.0943),
        0.5 + 0.5 * cos(colPhase + 4.1887)
    );
    float highlight = smoothstep(0.4, 0.48, abs(ribCoord - 0.5));
    col += vec3(highlight * 0.6);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
