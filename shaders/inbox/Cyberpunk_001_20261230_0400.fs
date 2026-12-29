/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Brilliant cyan and magenta laser bars project from stadium structural ribs toward an infinite vanishing point.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float r = abs(p.x) / max(abs(p.y), 0.01);
    
    float grid = abs(sin(p.y * 5.0 - t * 4.0 + audio * 5.0));
    grid = smoothstep(0.1, 0.0, grid);
    
    float gate = smoothstep(0.8, 0.2, abs(p.x) + abs(p.y) * 0.5);
    
    vec3 col = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.0, 0.8), r * 0.5);
    col *= (grid + gate * 0.5) * (uGlow + audio * 2.0);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
