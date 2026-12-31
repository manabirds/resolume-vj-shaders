/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A multi-layered polar rose curve unfolds intricate lotus petal geometries that slowly rotate outward on a deep black background, framing a clean center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    int maxLayers = int(uLayers + 0.5);
    
    for(int i = 0; i < 5; i++) {
        if(float(i) >= float(maxLayers)) continue;
        float fi = float(i);
        float rotAngle = t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * (0.5 + fi * 0.2);
        float th = theta + rotAngle;
        float roseR = 0.35 + 0.05 * fi + audio * 0.1;
        float curve = abs(r - roseR * abs(cos(uPetals * th)));
        
        vec3 layerCol = 0.5 + 0.5 * cos(fi * 1.0 + vec3(0.0, 2.0, 4.0));
        col += layerCol * (uGlow / (curve + 0.001));
    }
    
    float centerMask = smoothstep(0.1, 0.3, r);
    col *= centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
