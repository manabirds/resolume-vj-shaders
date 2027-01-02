/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tilted celestial astrolabe orbital rings intersect at skewed angles, tracing precise navigational curves around an open, untouched center screen zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = TIME * uSpeed + phase * 6.2831853;
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    // Outer degree tick ring
    float tickDist = abs(r - 0.65);
    float tickPattern = abs(sin(theta * uTicks)) * step(tickDist, 0.015);
    col += vec3(0.9, 0.7, 0.3) * tickPattern * (1.5 + aMid * 2.0);
    
    // Tilted orbital rings
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float angleOffset = t * (0.5 + fi * 0.3) + fi * 1.57079;
        float c = cos(angleOffset);
        float s = sin(angleOffset);
        
        vec2 p = uv;
        float xRot = p.x * c - p.y * s;
        float yRot = (p.x * s + p.y * c) / (0.4 + uTilt);
        float orbitR = sqrt(xRot * xRot + yRot * yRot);
        
        float ringD = abs(orbitR - (0.35 + fi * 0.08));
        float ringInt = 0.004 / (ringD + 0.002);
        
        vec3 ringCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.8, 0.2), fi / 3.0);
        col += ringCol * ringInt * (0.8 + aMid * 1.5);
    }
    
    // Safe center exclusion
    col *= smoothstep(0.25, 0.35, r);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
