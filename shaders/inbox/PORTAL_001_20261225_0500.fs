/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal with twist rotation.", "CREDIT": "Expert VJ", "CATEGORIES": ["PORTAL"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioMod = shapeAudio(uAudioLow);
    
    for (int i = 0; i < 12; i++) {
        float id = float(i);
        float scale = exp(-fract(id / 12.0 - loopProgress) * 3.0);
        
        float theta = t * uTwist + id;
        float c = cos(theta), s = sin(theta);
        mat2 rot = mat2(c, -s, s, c);
        vec2 p = rot * uv * (2.0 + scale);
        
        float a = atan(p.y, p.x);
        float sector = 6.2831853 / uSides;
        float d = cos(floor(0.5 + a / sector) * sector - a) * length(p);
        
        float frame = smoothstep(uFrameWidth, 0.0, abs(d - 0.5));
        col += vec3(0.0, 0.9, 1.0) * frame * scale * (1.0 + audioMod);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
