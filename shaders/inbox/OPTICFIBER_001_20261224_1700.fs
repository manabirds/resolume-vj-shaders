/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial glowing optical fiber strands with logo safe zone", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }
    
    float theta = atan(uv.y, uv.x);
    float sector = 6.2831853 / uFiberCount;
    float id = floor(theta / sector);
    float localTheta = mod(theta, sector) - sector * 0.5;
    
    float fiber = 1.0 - smoothstep(0.0, 0.03, abs(localTheta * r));
    float pulse = sin(r * uPulseRate * 10.0 - t * 4.0 + id);
    pulse = max(0.0, pulse);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float intensity = fiber * (pulse + 0.2) * (1.0 + audioKick * 2.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * intensity * uGlow;
    col += vec3(0.2, 1.0, 0.6) * pulse * intensity;
    
    float luma = max(col.r, max(col.g, col.b));
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
