/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Procedural Digital Pixel Data Rain [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float highPulse = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    
    float colX = floor(uv.x * uColumns);
    float colFract = fract(uv.x * uColumns) - 0.5;
    
    float rndCol = hash(colX * 31.41);
    if (rndCol > uDensity) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float fallSpeed = 0.5 + rndCol * 1.5;
    float headY = fract(-t * fallSpeed + rndCol * 5.0) * 2.2 - 1.1;
    float distY = headY - uv.y;
    
    vec3 col = vec3(0.0);
    if (distY > 0.0 && distY < uTailLength) {
        float tailFade = 1.0 - (distY / uTailLength);
        float pixelY = floor(uv.y * (uColumns * 1.6));
        float charHash = hash(pixelY * 17.1 + colX * 7.3 + floor(TIME * 6.0));
        float bitMask = charHash > 0.35 ? 1.0 : 0.1;
        
        float bar = smoothstep(0.42, 0.35, abs(colFract));
        float headBright = smoothstep(0.04, 0.0, distY);
        
        vec3 tailCol = mix(vec3(0.0, 0.8, 0.5), vec3(0.0, 1.0, 0.9), tailFade);
        vec3 headCol = vec3(1.0, 1.0, 1.0);
        
        col = mix(tailCol * pow(tailFade, 1.5), headCol, headBright) * bitMask * bar;
        col *= (1.0 + highPulse * 2.0);
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
