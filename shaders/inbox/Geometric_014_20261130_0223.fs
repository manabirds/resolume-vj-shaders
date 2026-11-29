/*{version: "2.0",name: "SacredMandalaTunnel",description: "Sacred geometry kaleidoscopic mandala infinite polygonal tunnel for Layer 3 overlays",parameters: [{name: "speed",label: "Animation Speed",type: "float",min: 0.1,max: 3.0,default: 0.8},{name: "hueShift",label: "Hue Shift",type: "float",min: 0.0,max: 1.0,default: 0.15},{name: "complexity",label: "Mandala Complexity",type: "float",min: 3.0,max: 12.0,default: 6.0},{name: "tunnelDepth",label: "Tunnel Zoom",type: "float",min: 0.2,max: 5.0,default: 1.5},{name: "rotationAmt",label: "Twist Rotation",type: "float",min: -2.0,max: 2.0,default: 0.5},{name: "pulse",label: "Audio Pulse Intensity",type: "float",min: 0.0,max: 2.0,default: 0.5}]}*/

#ifdef GL_ES
precision mediump float;
#endif

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67);
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * speed * 0.2;
    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    
    float segments = complexity;
    angle = mod(angle + t * rotationAmt, 6.28318 / segments);
    angle = abs(angle - 3.14159 / segments);
    
    vec2 q = vec2(cos(angle), sin(angle)) * radius;
    
    float d = 0.0;
    vec3 finalColor = vec3(0.0);
    
    for(int i = 0; i < 4; i++) {
        q = fract(q * tunnelDepth + t * 0.1) - 0.5;
        
        float len = length(q) * exp(-length(uv) * 0.5);
        
        vec3 col = palette(len + float(i) * 0.25 + hueShift + t);
        
        len = sin(len * 8.0 + t * 2.0 + pulse) / 8.0;
        len = abs(len);
        len = pow(0.01 / len, 1.2);
        
        finalColor += col * len;
    }
    
    float luma = dot(finalColor, vec3(0.299, 0.587, 0.114));
    luma = clamp(luma, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, luma);
}