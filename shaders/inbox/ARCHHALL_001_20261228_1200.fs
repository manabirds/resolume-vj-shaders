/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer4 / Main Visual] Rounded neon light arches stretch infinitely into the distance, casting sharp glowing reflections onto a wet obsidian floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    float zDist = 1.0 / (abs(uv.y) + 0.05);
    float xCoord = uv.x * zDist;
    
    float archId = mod(zDist - t * 4.0 * uArchSpacing, 10.0);
    float archEdge = abs(abs(xCoord) - 1.2) + abs(uv.y - 0.2);
    
    float glow = 0.05 / (archEdge + 0.02) * exp(-archId * uFogDensity);
    col += vec3(0.0, 0.7, 1.0) * glow * (1.0 + uAudioLow);
    
    if (uv.y < 0.0) {
        float refY = -uv.y + uReflectBlur * sin(uv.x * 20.0 + t);
        float refZ = 1.0 / (refY + 0.05);
        col += vec3(0.2, 0.4, 0.8) * 0.3 * exp(-refZ * uFogDensity);
    }
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
