/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Endless glowing neon arches cast sharp chromatic reflections across a glossy obsidian wet floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p.y += t;
    
    float z = mod(p.y, uArchSpacing);
    float arch = abs(abs(p.x) - 0.8);
    float mask = smoothstep(0.08, 0.0, arch) * smoothstep(0.2, 0.0, abs(z - uArchSpacing * 0.5));
    
    vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.1, 0.8), abs(uv.x)) * mask * (uGlow + audio * 2.0);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
