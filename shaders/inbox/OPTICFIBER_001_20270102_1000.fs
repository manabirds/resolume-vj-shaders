/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Slender curving optical fiber strands fan radially outward from a clean pitch-black central safe circle, carrying high-speed light pulses that burst into pinpoint diamond sparks at every tapered filament tip.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.01);
    float r = length(uv);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float fiberIdx = floor((theta + 3.14159) / (6.28318 / uFiberCount));
    float localTheta = fract((theta + 3.14159) / (6.28318 / uFiberCount)) - 0.5;
    
    float strand = exp(-abs(localTheta) * 40.0) * smoothstep(uCenterGap, uCenterGap + 0.1, r);
    float pulse = sin(r * 20.0 - t * uPulseRate * 3.0 + fiberIdx + audioMod * 4.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * strand * (0.5 + 0.5 * max(pulse, 0.0)) * uGlow;
    col += vec3(1.0, 1.0, 1.0) * step(0.95, fract(r * 5.0 - t * 2.0)) * strand;
    
    col = col / (1.0 + col);
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
