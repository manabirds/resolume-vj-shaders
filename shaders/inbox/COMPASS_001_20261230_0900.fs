/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Slanted elliptical navigation tracks drift along inclined ecliptic planes with differential orbital timing, cradling an open dark zenith while blazing cardinal notches lock in passing alignment. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    float midBeat = shapeAudio(uAudioMid);
    
    vec3 col = vec3(0.0);
    
    // 4-layer tilted Keplerian orbital rings
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float ang = t * (0.8 / (1.0 + fi * 0.4)) * ((i % 2 == 0) ? 1.0 : -1.0);
        mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        
        vec2 p = rot * uv;
        p.y /= max(1.0 - uTilt * 0.55, 0.2);
        
        float r = length(p);
        float targetR = 0.38 + fi * 0.12;
        float d = abs(r - targetR);
        
        float aa = max(fwidth(d), 0.001);
        float ring = smoothstep(aa * 2.0, 0.0, d);
        float glow = 0.004 / (d + 0.002);
        
        vec3 ringCol = (i == 0) ? vec3(1.0, 0.8, 0.25) : ((i == 1) ? vec3(0.0, 0.85, 1.0) : vec3(0.9, 0.95, 1.0));
        col += ringCol * (ring + glow * 0.6) * (1.0 + midBeat * 0.8);
    }
    
    // Outer Azimuth Ticks & Cardinal Indicators
    float rUV = length(uv);
    float theta = atan(uv.y, uv.x);
    float ticks = abs(sin(theta * (uTicks * 0.5)));
    float tickMask = smoothstep(0.85, 0.96, ticks) * step(0.48, rUV) * step(rUV, 0.52);
    
    float cardinal = abs(sin(theta * 2.0));
    float cardinalMask = smoothstep(0.97, 0.999, cardinal) * step(0.36, rUV) * step(rUV, 0.54);
    
    col += vec3(0.85, 0.92, 1.0) * tickMask * 1.5;
    col += vec3(1.0, 0.75, 0.2) * cardinalMask * 2.5;
    
    // Unobstructed dark zenith hollow
    col *= smoothstep(0.24, 0.35, rUV);
    
    // Black cut and alpha
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
