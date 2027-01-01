/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A symmetrical futuristic hallway of glowing rounded arches stretches infinitely over a glossy wet mirror floor reflecting neon light.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass + uAudioLow);
    float mid = shapeAudio(audioMid + uAudioMid);
    
    vec3 col = vec3(0.0);
    
    if (uv.y < 0.0) {
        // Reflection pass
        vec2 suv = vec2(uv.x, -uv.y - uReflectBlur * sin(uv.x * 20.0 + t));
        // Draw mirrored simplified structure
        float d = abs(suv.x) - 0.6;
        col += vec3(0.0, 0.4, 0.8) * smoothstep(0.02, 0.0, abs(d)) * 0.5;
    } else {
        // Corridor pass
        float z = mod(1.0 / (abs(uv.y) + 0.05) - t * 2.0, 10.0);
        float arch = abs(abs(uv.x) - (0.8 - z * 0.05));
        float glow = 0.01 / (arch + 0.01) * (1.0 + bass * 2.0);
        col += vec3(0.0, 0.9, 1.0) * glow * exp(-z * 0.2 * uFogDensity);
        
        // Ceiling/Walls structure
        float side = abs(uv.x) - 0.8;
        col += vec3(0.8, 0.1, 0.9) * (0.01 / (abs(side) + 0.01)) * (0.5 + mid);
    }
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
