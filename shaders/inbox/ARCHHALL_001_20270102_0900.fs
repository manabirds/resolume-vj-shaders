/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Monumental rounded neon light arches march symmetrically toward a vanishing horizon, casting rippled inverted reflections across an endless dark obsidian wet mirror floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.01, 0.02, 0.04);
    
    float z = fract(uv.y * 2.0 - t * 0.5);
    float arch = smoothstep(0.4, 0.42, abs(uv.x)) * smoothstep(0.45, 0.42, abs(uv.x));
    col += vec3(0.0, 0.7, 1.0) * arch * (1.0 + aLow * 2.0) * uGlow;
    
    if (uv.y < 0.0) {
        col *= 0.6 + 0.4 * vec3(0.1, 0.3, 0.5);
    }
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
