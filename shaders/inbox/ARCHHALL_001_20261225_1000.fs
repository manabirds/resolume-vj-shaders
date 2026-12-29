/*{ "ISFVSN": "2.0", "CATEGORIES": [ "ARCHHALL" ], "DESCRIPTION": "[Layer4 / Main Visual] Symmetrical futuristic corridor of glowing neon arches over a wet mirror floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioPulseLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioPulseMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float horizon = -0.2;
    
    if (uv.y < horizon) {
        // Floor reflection with ripple
        float dy = horizon - uv.y;
        vec2 fuv = vec2(uv.x / (dy + 0.01), 1.0 / (dy + 0.01) + t * 0.5);
        fuv.x += sin(fuv.y * 10.0 + t) * uReflectBlur;
        
        float grid = abs(fract(fuv.x * 2.0) - 0.5) / fwidth(fuv.x * 2.0);
        float line = smoothstep(0.1, 0.0, grid);
        col = mix(vec3(0.02, 0.05, 0.1), vec3(0.0, 0.8, 1.0), line * (1.0 - dy / 0.8));
        col *= 0.5;
    } else {
        // Corridor arches
        float depth = 1.0 / (uv.y - horizon + 0.05);
        float z = depth - TIME * uSpeed * 2.0;
        
        vec2 cuv = vec2(uv.x * depth, z);
        float archId = floor(cuv.y / uArchSpacing);
        cuv.y = mod(cuv.y, uArchSpacing) - uArchSpacing * 0.5;
        
        float d = abs(abs(cuv.x) - 1.2) + abs(cuv.y);
        float arch = smoothstep(0.08, 0.02, d);
        
        vec3 archColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.0, 0.8), sin(archId + t) * 0.5 + 0.5);
        archColor *= (1.0 + audioPulseLow * 2.0);
        
        col += archColor * arch * uGlow * min(depth * 0.2, 1.0);
        
        // Atmospheric haze
        float fog = exp(-depth * uFogDensity * 0.1);
        col = mix(vec3(0.01, 0.02, 0.05), col, fog);
    }
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
