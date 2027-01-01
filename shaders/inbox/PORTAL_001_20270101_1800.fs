/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An infinite-mirror polygonal neon portal draws the eye down a recursive geometric tunnel rotating into deep space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

float polygonSDF(vec2 p, float sides) {
    float a = atan(p.x, p.y) + PI;
    float r = length(p);
    float sector = 6.2831853 / sides;
    a = mod(a, sector) - sector * 0.5;
    return cos(a) * r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass + uAudioLow);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float scaleFactor = exp(-fract(fi / 12.0 - t * 0.2 + bass * 0.1) * 3.0);
        float angle = fi * uTwist + t;
        
        mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
        vec2 p = rot * uv * scaleFactor;
        
        float d = abs(polygonSDF(p, uSides) - 0.4);
        float line = smoothstep(uFrameWidth, 0.0, d);
        
        vec3 frameCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.2, 1.0), fi / 12.0);
        col += frameCol * line * scaleFactor;
    }
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
