/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A vertical stack of motorized kinetic LED rings rotates independently, displaying dynamic chasing color segments.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 7; i++) {
        float fi = float(i) - 3.0;
        float yOffset = fi * 0.12 + 0.03 * sin(t + fi);
        float radius = 0.35 + 0.02 * cos(fi + t);
        float tilt = uTiltAmp * cos(t * 0.5 + fi);
        
        vec2 ringP = uv - vec2(0.0, yOffset);
        ringP.y /= (1.0 + tilt);
        
        float dist = abs(length(ringP) - radius);
        if (dist < 0.04) {
            float angle = atan(ringP.y, ringP.x);
            float segId = floor((angle + 3.14159) / 6.2831853 * uSegCount);
            float segHash = fract(sin(segId * 12.9898 + fi) * 43758.5453);
            
            float chase = step(0.5, sin(segId + TIME * uChaseSpeed + segHash * 6.28));
            chase += shapeAudio(uAudioLow);
            
            vec3 ringColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.9, 1.0), segHash);
            col += ringColor * chase * smoothstep(0.04, 0.005, dist) * uGlow * (1.0 - abs(fi) * 0.15);
        }
    }
    
    col = acesApprox(col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode > 0.5 ? layer3Alpha(col, 0.02, 0.08) : 1.0;
    alpha *= clamp(luma * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
