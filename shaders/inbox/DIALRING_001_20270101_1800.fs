/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic glowing chronograph dials and segmented data rings frame a pristine, unblemished center logo circle.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBass = shapeAudio(audioBass + uAudioLow);
    float audioTreble = shapeAudio(audioHigh + uAudioHigh);
    
    vec3 col = vec3(0.0);
    
    if (r > uCenterGap) {
        for (float i = 1.0; i <= 8.0; i++) {
            if (i > uRingCount) break;
            float ringR = uCenterGap + i * 0.05 * uScale;
            float dist = abs(r - ringR);
            float dir = (mod(i, 2.0) == 0.0 ? 1.0 : -1.0) * uDirection;
            float seg = sin(theta * (i * 3.0) + t * dir * (1.0 + i * 0.2) + audioBass * 2.0);
            float mask = step(0.2, seg);
            
            float tickAngle = mod(theta * uTickDensity, 6.2831853);
            float tick = step(6.0, tickAngle);
            
            float intensity = (0.01 / (dist + 0.002)) * mask * (0.6 + 0.4 * tick);
            
            vec3 ringCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.9, 0.95, 1.0), i / uRingCount);
            if (mod(i, 2.0) == 0.0) ringCol = mix(ringCol, vec3(0.1, 0.3, 0.9), 0.5);
            
            col += ringCol * intensity * uGlow * (1.0 + audioTreble);
        }
    }
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
