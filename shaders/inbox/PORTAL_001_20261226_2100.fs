/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An endless succession of nested luminous octagonal frames recedes into absolute darkness, reflecting jagged ultraviolet edges along steep geometric slopes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

float sdPolygon(vec2 p, float r, int n) {
    float an = 6.2831853 / float(n);
    float th = atan(p.y, p.x);
    float bn = mod(th - an * 0.5, an) - an * 0.5;
    vec2 q = length(p) * vec2(cos(bn), abs(sin(bn)));
    return q.x - r * cos(an * 0.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float bass = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    int sidesInt = int(clamp(uSides, 4.0, 10.0));
    
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 12.0 - t * 0.25) * 3.0) * (1.0 + bass * 0.3);
        
        float angle = uTwist * fi + t * 0.5;
        float c = cos(angle), s = sin(angle);
        mat2 rot = mat2(c, -s, s, c);
        vec2 pRot = rot * uv / scale;
        
        float d = abs(sdPolygon(pRot, 0.8, sidesInt));
        float glow = smoothstep(uFrameWidth + 0.015, uFrameWidth, d) * smoothstep(0.0, 0.02, d);
        
        vec3 ringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.1, 0.9), fract(fi * 0.15 + t * 0.1));
        col += ringCol * glow * scale * 2.0;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
