/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Extremely fine glowing optic threads shoot outward from a dark circular core, terminating in bright pinpricks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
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
    
    float count = floor(uFiberCount + 0.5);
    float sector = 6.2831853 / count;
    float id = floor(theta / sector);
    float localTheta = mod(theta, sector) - sector * 0.5;
    
    float fiber = smoothstep(0.02, 0.0, abs(localTheta));
    float pulse = sin(r * 10.0 - t * uPulseRate * 4.0 + id) * 0.5 + 0.5;
    pulse *= (1.0 + 2.0 * shapeAudio(uAudioLow));
    
    float spark = smoothstep(0.6, 0.8, r) * pulse;
    
    vec3 col = vec3(0.1, 0.9, 0.8) * fiber * (0.3 + pulse * 0.7);
    col += vec3(0.9, 0.9, 1.0) * spark;
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
