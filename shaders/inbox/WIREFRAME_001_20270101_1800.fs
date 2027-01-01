/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A retro-futuristic perspective wireframe landscape scrolls endlessly toward a glowing horizon beneath a starry void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass + uAudioLow);
    
    vec3 col = vec3(0.0);
    float horizonY = -0.1;
    
    if (uv.y < horizonY) {
        float perspective = 1.0 / (horizonY - uv.y);
        vec2 p = vec2(uv.x * perspective, perspective - t * 2.0);
        
        float height = sin(p.x * 2.0 + t) * cos(p.y * 0.5) * uMountainHeight * (1.0 + bass);
        vec2 grid = abs(fract(p * uGridDensity * 0.5) - 0.5) / fwidth(p * uGridDensity * 0.5);
        float line = min(grid.x, grid.y);
        
        float gridMask = 1.0 - min(line, 1.0);
        col += vec3(0.0, 0.9, 1.0) * gridMask * perspective * 0.5;
    } else {
        float glow = uHorizonGlow / (abs(uv.y - horizonY) + 0.1);
        col += vec3(0.8, 0.2, 0.9) * glow * 0.2;
    }
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
