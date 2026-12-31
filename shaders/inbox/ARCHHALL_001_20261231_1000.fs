/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Sleek rounded neon light arches march endlessly into a central vanishing point while casting shimmering rippled reflections across a dark glossy wet mirror floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec3 col = vec3(0.01, 0.02, 0.05);
    float horizon = 0.0;
    
    if (uv.y < horizon) {
        // Wet Floor Reflection
        float reflY = horizon + (horizon - uv.y) + uReflectBlur * sin(uv.x * 20.0 + t * 4.0);
        vec2 ruv = vec2(uv.x / abs(reflY - horizon + 0.05), 1.5 / abs(reflY - horizon + 0.05) - t);
        float grid = abs(fract(ruv.x * 2.0) - 0.5) * abs(fract(ruv.y * 0.5) - 0.5);
        col += vec3(0.0, 0.3, 0.5) * smoothstep(0.4, 0.0, grid) * 0.4;
    } else {
        // Corridor Arches
        float z = 1.0 / (uv.y + 0.001);
        float id = floor(z * uArchSpacing - t);
        float f = fract(z * uArchSpacing - t);
        
        vec2 p = uv * z;
        p.x *= 1.2;
        
        float d = abs(max(abs(p.x) - 0.8, abs(p.y + 0.2) - 0.6)) - 0.05;
        float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 2.0 + pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5;
        
        float archLine = smoothstep(0.04, 0.0, abs(d));
        float intensity = archLine * (1.0 / (z * 0.5 + 0.2)) * (1.0 + audioBoost);
        
        vec3 neonColor = mix(vec3(0.0, 0.8, 0.9), vec3(0.8, 0.1, 0.9), sin(id * 0.5) * 0.5 + 0.5);
        col += neonColor * intensity * uGlow;
        
        // Atmospheric Haze
        float fog = exp(-z * uFogDensity * 0.1);
        col = mix(vec3(0.02, 0.01, 0.04), col, fog);
    }
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
