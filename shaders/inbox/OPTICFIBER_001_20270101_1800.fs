/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial glowing optical fiber strands emanate outward from a clean pitch-black center circular logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 32.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed * 0.4, 8.0);
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float fCount = floor(uFiberCount);
    float angleStep = 6.2831853 / fCount;
    float fiberId = floor((theta + 3.14159265) / angleStep);
    float aMod = mod(theta + 3.14159265, angleStep) - angleStep * 0.5;
    
    float strand = smoothstep(0.02, 0.0, abs(aMod) * r);
    float pulse = sin(r * 15.0 - t * uPulseRate + fiberId) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.9, 1.0) * strand * pulse * uGlow;
    col += vec3(1.0, 1.0, 1.0) * strand * smoothstep(0.8, 1.0, r) * (1.0 + kick * 2.0);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
