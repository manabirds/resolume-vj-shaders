/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Multi-axis celestial meridian bands precess along tilted Euler gimbal planes above pure darkness, pausing in crisp solstice alignments while fine star-pointer arcs trace orbiting nodes. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
    float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
    return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    
    float bass = shapedFft(audioBass, TIME, 0.4) * uAudioReact;
    float med = shapedFft(audioMed, TIME, 0.8) * uAudioReact;
    float high = shapedFft(audioHigh, TIME, 1.6) * uAudioReact;
    
    vec3 col = vec3(0.0);
    
    // 3 tilted celestial rings
    for (int i = 0; i < 3; i++) {
        float fi = float(i);
        float yaw = t * (0.6 - fi * 0.25);
        float pitch = 0.65 + fi * 0.35 + bass * 0.1;
        
        // Solstice detent hold
        yaw += 0.15 * sin(yaw * 2.0);
        
        mat2 rotY = mat2(cos(yaw), -sin(yaw), sin(yaw), cos(yaw));
        vec2 p = rotY * uv;
        p.y /= max(cos(pitch), 0.25);
        
        float r = length(p);
        float ringR = uCenterGap + fi * 0.12;
        float d = abs(r - ringR);
        
        // Notches & meridian ticks
        float theta = atan(p.y, p.x);
        float ticks = abs(sin(theta * (24.0 + fi * 12.0)));
        float notch = smoothstep(0.9, 0.98, ticks) * step(ringR - 0.02, r) * step(r, ringR + 0.02);
        
        float aa = max(fwidth(d), 0.001);
        float ringLine = smoothstep(aa * 2.0, 0.0, d);
        float glowEffect = (uGlow * 0.005) / (d + 0.002);
        
        vec3 ringColor = (fi == 0.0) ? vec3(0.2, 0.8, 1.0) : ((fi == 1.0) ? vec3(1.0, 0.8, 0.3) : vec3(0.7, 0.4, 1.0));
        col += ringColor * (ringLine + glowEffect * 0.7) * (1.0 + med * 0.6);
        col += vec3(1.0) * notch * (1.2 + high * 1.5);
    }
    
    // Pointer needle sweep
    float needleAng = t * 1.2;
    vec2 needleDir = vec2(cos(needleAng), sin(needleAng));
    float needleDist = abs(dot(uv, vec2(-needleDir.y, needleDir.x)));
    float pointerLen = length(uv);
    float needleMask = step(uCenterGap, pointerLen) * step(pointerLen, uCenterGap + 0.36) * smoothstep(0.004, 0.0, needleDist);
    col += vec3(1.0, 0.9, 0.7) * needleMask * 2.0;
    
    // Clean center logo protection zone
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.01, length(uv));
    
    col *= uExposure;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
