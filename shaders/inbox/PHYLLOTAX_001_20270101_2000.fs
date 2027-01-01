/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing diamond nodes arrange themselves along precise golden-ratio spiral tracks radiating from the center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.36, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if(r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float logR = log(max(r, 1e-3));
    float spiralWave = sin(uArmA * theta + uArmB * logR - t * 2.0);
    float intensity = exp(-abs(spiralWave) * (4.0 / uNodeSize));
    
    float audioMod = 1.0 + shapeAudio(uAudioLow) * 1.5;
    intensity *= audioMod;
    
    vec3 col = vec3(0.1, 0.85, 1.0) * intensity;
    col += vec3(0.6, 0.2, 0.9) * intensity * 0.5;
    
    col = col / (1.0 + col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
