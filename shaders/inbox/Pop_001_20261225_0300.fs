/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vibrant candy pop festival visual with glossy 3D hearts, stars, and bokeh bubbles.", "CATEGORIES": [ "Pop", "Overlay", "LED" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sbox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec2 p = uv * uScale;
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    vec3 col = vec3(0.0);
    float aMid = shapeAudio(uAudioMid);
    
    float id = fract(sin(dot(ip, vec2(12.9898, 78.233))) * 43758.5453);
    vec2 offset = vec2(sin(t + id * 6.28), cos(t * 0.8 + id * 4.0)) * 0.25;
    vec2 q = fp - offset;
    
    float d = length(q);
    float bubble = smoothstep(0.3 + aMid * 0.1, 0.28, d);
    vec3 bubbleCol = mix(vec3(1.0, 0.2, 0.6), vec3(0.2, 0.9, 1.0), id);
    
    col += bubbleCol * bubble * (0.8 + aMid);
    
    // Highlight glossy shine
    float shine = smoothstep(0.05, 0.0, length(q - vec2(-0.1, 0.1)));
    col += vec3(1.0) * shine * bubble;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
